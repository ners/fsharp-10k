namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo809 =
    | Foo of Foo808
    | Bar

[<RequireQualifiedAccess>]
module Foo809 =
    let foo: Foo809 = Foo809.Foo Foo808.foo

    let tryGetFoo (foo: Foo809) : Foo808 option =
        match foo with
        | Foo809.Foo foo -> Some foo
        | Foo809.Bar -> None
