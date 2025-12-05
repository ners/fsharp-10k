namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7208 =
    | Foo of Foo7207
    | Bar

[<RequireQualifiedAccess>]
module Foo7208 =
    let foo: Foo7208 = Foo7208.Foo Foo7207.foo

    let tryGetFoo (foo: Foo7208) : Foo7207 option =
        match foo with
        | Foo7208.Foo foo -> Some foo
        | Foo7208.Bar -> None
