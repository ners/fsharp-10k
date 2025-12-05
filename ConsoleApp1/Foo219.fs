namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo219 =
    | Foo of Foo218
    | Bar

[<RequireQualifiedAccess>]
module Foo219 =
    let foo: Foo219 = Foo219.Foo Foo218.foo

    let tryGetFoo (foo: Foo219) : Foo218 option =
        match foo with
        | Foo219.Foo foo -> Some foo
        | Foo219.Bar -> None
