namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo527 =
    | Foo of Foo526
    | Bar

[<RequireQualifiedAccess>]
module Foo527 =
    let foo: Foo527 = Foo527.Foo Foo526.foo

    let tryGetFoo (foo: Foo527) : Foo526 option =
        match foo with
        | Foo527.Foo foo -> Some foo
        | Foo527.Bar -> None
