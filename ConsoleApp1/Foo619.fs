namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo619 =
    | Foo of Foo618
    | Bar

[<RequireQualifiedAccess>]
module Foo619 =
    let foo: Foo619 = Foo619.Foo Foo618.foo

    let tryGetFoo (foo: Foo619) : Foo618 option =
        match foo with
        | Foo619.Foo foo -> Some foo
        | Foo619.Bar -> None
