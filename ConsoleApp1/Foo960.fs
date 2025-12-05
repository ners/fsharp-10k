namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo960 =
    | Foo of Foo959
    | Bar

[<RequireQualifiedAccess>]
module Foo960 =
    let foo: Foo960 = Foo960.Foo Foo959.foo

    let tryGetFoo (foo: Foo960) : Foo959 option =
        match foo with
        | Foo960.Foo foo -> Some foo
        | Foo960.Bar -> None
