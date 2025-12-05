namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8422 =
    | Foo of Foo8421
    | Bar

[<RequireQualifiedAccess>]
module Foo8422 =
    let foo: Foo8422 = Foo8422.Foo Foo8421.foo

    let tryGetFoo (foo: Foo8422) : Foo8421 option =
        match foo with
        | Foo8422.Foo foo -> Some foo
        | Foo8422.Bar -> None
