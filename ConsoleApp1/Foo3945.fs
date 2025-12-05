namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3945 =
    | Foo of Foo3944
    | Bar

[<RequireQualifiedAccess>]
module Foo3945 =
    let foo: Foo3945 = Foo3945.Foo Foo3944.foo

    let tryGetFoo (foo: Foo3945) : Foo3944 option =
        match foo with
        | Foo3945.Foo foo -> Some foo
        | Foo3945.Bar -> None
