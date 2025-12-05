namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7076 =
    | Foo of Foo7075
    | Bar

[<RequireQualifiedAccess>]
module Foo7076 =
    let foo: Foo7076 = Foo7076.Foo Foo7075.foo

    let tryGetFoo (foo: Foo7076) : Foo7075 option =
        match foo with
        | Foo7076.Foo foo -> Some foo
        | Foo7076.Bar -> None
