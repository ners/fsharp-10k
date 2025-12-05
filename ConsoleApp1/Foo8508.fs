namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8508 =
    | Foo of Foo8507
    | Bar

[<RequireQualifiedAccess>]
module Foo8508 =
    let foo: Foo8508 = Foo8508.Foo Foo8507.foo

    let tryGetFoo (foo: Foo8508) : Foo8507 option =
        match foo with
        | Foo8508.Foo foo -> Some foo
        | Foo8508.Bar -> None
