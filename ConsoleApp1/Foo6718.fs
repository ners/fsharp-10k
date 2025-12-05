namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6718 =
    | Foo of Foo6717
    | Bar

[<RequireQualifiedAccess>]
module Foo6718 =
    let foo: Foo6718 = Foo6718.Foo Foo6717.foo

    let tryGetFoo (foo: Foo6718) : Foo6717 option =
        match foo with
        | Foo6718.Foo foo -> Some foo
        | Foo6718.Bar -> None
