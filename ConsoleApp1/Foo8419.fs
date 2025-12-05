namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8419 =
    | Foo of Foo8418
    | Bar

[<RequireQualifiedAccess>]
module Foo8419 =
    let foo: Foo8419 = Foo8419.Foo Foo8418.foo

    let tryGetFoo (foo: Foo8419) : Foo8418 option =
        match foo with
        | Foo8419.Foo foo -> Some foo
        | Foo8419.Bar -> None
