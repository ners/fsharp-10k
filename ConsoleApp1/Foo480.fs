namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo480 =
    | Foo of Foo479
    | Bar

[<RequireQualifiedAccess>]
module Foo480 =
    let foo: Foo480 = Foo480.Foo Foo479.foo

    let tryGetFoo (foo: Foo480) : Foo479 option =
        match foo with
        | Foo480.Foo foo -> Some foo
        | Foo480.Bar -> None
