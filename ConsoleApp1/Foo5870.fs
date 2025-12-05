namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5870 =
    | Foo of Foo5869
    | Bar

[<RequireQualifiedAccess>]
module Foo5870 =
    let foo: Foo5870 = Foo5870.Foo Foo5869.foo

    let tryGetFoo (foo: Foo5870) : Foo5869 option =
        match foo with
        | Foo5870.Foo foo -> Some foo
        | Foo5870.Bar -> None
