namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo479 =
    | Foo of Foo478
    | Bar

[<RequireQualifiedAccess>]
module Foo479 =
    let foo: Foo479 = Foo479.Foo Foo478.foo

    let tryGetFoo (foo: Foo479) : Foo478 option =
        match foo with
        | Foo479.Foo foo -> Some foo
        | Foo479.Bar -> None
