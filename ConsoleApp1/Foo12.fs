namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo12 =
    | Foo of Foo11
    | Bar

[<RequireQualifiedAccess>]
module Foo12 =
    let foo: Foo12 = Foo12.Foo Foo11.foo

    let tryGetFoo (foo: Foo12) : Foo11 option =
        match foo with
        | Foo12.Foo foo -> Some foo
        | Foo12.Bar -> None
