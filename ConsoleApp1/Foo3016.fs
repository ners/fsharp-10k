namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3016 =
    | Foo of Foo3015
    | Bar

[<RequireQualifiedAccess>]
module Foo3016 =
    let foo: Foo3016 = Foo3016.Foo Foo3015.foo

    let tryGetFoo (foo: Foo3016) : Foo3015 option =
        match foo with
        | Foo3016.Foo foo -> Some foo
        | Foo3016.Bar -> None
