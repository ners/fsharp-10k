namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5619 =
    | Foo of Foo5618
    | Bar

[<RequireQualifiedAccess>]
module Foo5619 =
    let foo: Foo5619 = Foo5619.Foo Foo5618.foo

    let tryGetFoo (foo: Foo5619) : Foo5618 option =
        match foo with
        | Foo5619.Foo foo -> Some foo
        | Foo5619.Bar -> None
