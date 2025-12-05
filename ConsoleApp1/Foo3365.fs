namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3365 =
    | Foo of Foo3364
    | Bar

[<RequireQualifiedAccess>]
module Foo3365 =
    let foo: Foo3365 = Foo3365.Foo Foo3364.foo

    let tryGetFoo (foo: Foo3365) : Foo3364 option =
        match foo with
        | Foo3365.Foo foo -> Some foo
        | Foo3365.Bar -> None
