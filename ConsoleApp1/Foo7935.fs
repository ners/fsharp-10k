namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7935 =
    | Foo of Foo7934
    | Bar

[<RequireQualifiedAccess>]
module Foo7935 =
    let foo: Foo7935 = Foo7935.Foo Foo7934.foo

    let tryGetFoo (foo: Foo7935) : Foo7934 option =
        match foo with
        | Foo7935.Foo foo -> Some foo
        | Foo7935.Bar -> None
