namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo236 =
    | Foo of Foo235
    | Bar

[<RequireQualifiedAccess>]
module Foo236 =
    let foo: Foo236 = Foo236.Foo Foo235.foo

    let tryGetFoo (foo: Foo236) : Foo235 option =
        match foo with
        | Foo236.Foo foo -> Some foo
        | Foo236.Bar -> None
