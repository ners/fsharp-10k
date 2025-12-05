namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7936 =
    | Foo of Foo7935
    | Bar

[<RequireQualifiedAccess>]
module Foo7936 =
    let foo: Foo7936 = Foo7936.Foo Foo7935.foo

    let tryGetFoo (foo: Foo7936) : Foo7935 option =
        match foo with
        | Foo7936.Foo foo -> Some foo
        | Foo7936.Bar -> None
