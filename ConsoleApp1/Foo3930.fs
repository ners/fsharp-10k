namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3930 =
    | Foo of Foo3929
    | Bar

[<RequireQualifiedAccess>]
module Foo3930 =
    let foo: Foo3930 = Foo3930.Foo Foo3929.foo

    let tryGetFoo (foo: Foo3930) : Foo3929 option =
        match foo with
        | Foo3930.Foo foo -> Some foo
        | Foo3930.Bar -> None
