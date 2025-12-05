namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8406 =
    | Foo of Foo8405
    | Bar

[<RequireQualifiedAccess>]
module Foo8406 =
    let foo: Foo8406 = Foo8406.Foo Foo8405.foo

    let tryGetFoo (foo: Foo8406) : Foo8405 option =
        match foo with
        | Foo8406.Foo foo -> Some foo
        | Foo8406.Bar -> None
