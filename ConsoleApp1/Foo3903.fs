namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3903 =
    | Foo of Foo3902
    | Bar

[<RequireQualifiedAccess>]
module Foo3903 =
    let foo: Foo3903 = Foo3903.Foo Foo3902.foo

    let tryGetFoo (foo: Foo3903) : Foo3902 option =
        match foo with
        | Foo3903.Foo foo -> Some foo
        | Foo3903.Bar -> None
