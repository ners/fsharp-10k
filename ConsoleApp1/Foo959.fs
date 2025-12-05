namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo959 =
    | Foo of Foo958
    | Bar

[<RequireQualifiedAccess>]
module Foo959 =
    let foo: Foo959 = Foo959.Foo Foo958.foo

    let tryGetFoo (foo: Foo959) : Foo958 option =
        match foo with
        | Foo959.Foo foo -> Some foo
        | Foo959.Bar -> None
