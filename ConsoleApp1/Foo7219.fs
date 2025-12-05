namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7219 =
    | Foo of Foo7218
    | Bar

[<RequireQualifiedAccess>]
module Foo7219 =
    let foo: Foo7219 = Foo7219.Foo Foo7218.foo

    let tryGetFoo (foo: Foo7219) : Foo7218 option =
        match foo with
        | Foo7219.Foo foo -> Some foo
        | Foo7219.Bar -> None
