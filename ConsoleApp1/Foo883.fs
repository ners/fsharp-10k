namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo883 =
    | Foo of Foo882
    | Bar

[<RequireQualifiedAccess>]
module Foo883 =
    let foo: Foo883 = Foo883.Foo Foo882.foo

    let tryGetFoo (foo: Foo883) : Foo882 option =
        match foo with
        | Foo883.Foo foo -> Some foo
        | Foo883.Bar -> None
