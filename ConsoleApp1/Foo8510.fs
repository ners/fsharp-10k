namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8510 =
    | Foo of Foo8509
    | Bar

[<RequireQualifiedAccess>]
module Foo8510 =
    let foo: Foo8510 = Foo8510.Foo Foo8509.foo

    let tryGetFoo (foo: Foo8510) : Foo8509 option =
        match foo with
        | Foo8510.Foo foo -> Some foo
        | Foo8510.Bar -> None
