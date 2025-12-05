namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3602 =
    | Foo of Foo3601
    | Bar

[<RequireQualifiedAccess>]
module Foo3602 =
    let foo: Foo3602 = Foo3602.Foo Foo3601.foo

    let tryGetFoo (foo: Foo3602) : Foo3601 option =
        match foo with
        | Foo3602.Foo foo -> Some foo
        | Foo3602.Bar -> None
