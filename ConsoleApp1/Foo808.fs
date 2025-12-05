namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo808 =
    | Foo of Foo807
    | Bar

[<RequireQualifiedAccess>]
module Foo808 =
    let foo: Foo808 = Foo808.Foo Foo807.foo

    let tryGetFoo (foo: Foo808) : Foo807 option =
        match foo with
        | Foo808.Foo foo -> Some foo
        | Foo808.Bar -> None
