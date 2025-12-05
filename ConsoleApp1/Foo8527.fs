namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8527 =
    | Foo of Foo8526
    | Bar

[<RequireQualifiedAccess>]
module Foo8527 =
    let foo: Foo8527 = Foo8527.Foo Foo8526.foo

    let tryGetFoo (foo: Foo8527) : Foo8526 option =
        match foo with
        | Foo8527.Foo foo -> Some foo
        | Foo8527.Bar -> None
