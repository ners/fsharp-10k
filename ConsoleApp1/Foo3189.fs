namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3189 =
    | Foo of Foo3188
    | Bar

[<RequireQualifiedAccess>]
module Foo3189 =
    let foo: Foo3189 = Foo3189.Foo Foo3188.foo

    let tryGetFoo (foo: Foo3189) : Foo3188 option =
        match foo with
        | Foo3189.Foo foo -> Some foo
        | Foo3189.Bar -> None
