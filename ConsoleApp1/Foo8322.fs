namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8322 =
    | Foo of Foo8321
    | Bar

[<RequireQualifiedAccess>]
module Foo8322 =
    let foo: Foo8322 = Foo8322.Foo Foo8321.foo

    let tryGetFoo (foo: Foo8322) : Foo8321 option =
        match foo with
        | Foo8322.Foo foo -> Some foo
        | Foo8322.Bar -> None
