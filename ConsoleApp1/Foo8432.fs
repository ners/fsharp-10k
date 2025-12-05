namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8432 =
    | Foo of Foo8431
    | Bar

[<RequireQualifiedAccess>]
module Foo8432 =
    let foo: Foo8432 = Foo8432.Foo Foo8431.foo

    let tryGetFoo (foo: Foo8432) : Foo8431 option =
        match foo with
        | Foo8432.Foo foo -> Some foo
        | Foo8432.Bar -> None
