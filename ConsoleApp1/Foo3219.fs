namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3219 =
    | Foo of Foo3218
    | Bar

[<RequireQualifiedAccess>]
module Foo3219 =
    let foo: Foo3219 = Foo3219.Foo Foo3218.foo

    let tryGetFoo (foo: Foo3219) : Foo3218 option =
        match foo with
        | Foo3219.Foo foo -> Some foo
        | Foo3219.Bar -> None
