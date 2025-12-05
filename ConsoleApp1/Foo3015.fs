namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3015 =
    | Foo of Foo3014
    | Bar

[<RequireQualifiedAccess>]
module Foo3015 =
    let foo: Foo3015 = Foo3015.Foo Foo3014.foo

    let tryGetFoo (foo: Foo3015) : Foo3014 option =
        match foo with
        | Foo3015.Foo foo -> Some foo
        | Foo3015.Bar -> None
