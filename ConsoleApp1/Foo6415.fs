namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6415 =
    | Foo of Foo6414
    | Bar

[<RequireQualifiedAccess>]
module Foo6415 =
    let foo: Foo6415 = Foo6415.Foo Foo6414.foo

    let tryGetFoo (foo: Foo6415) : Foo6414 option =
        match foo with
        | Foo6415.Foo foo -> Some foo
        | Foo6415.Bar -> None
