namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8426 =
    | Foo of Foo8425
    | Bar

[<RequireQualifiedAccess>]
module Foo8426 =
    let foo: Foo8426 = Foo8426.Foo Foo8425.foo

    let tryGetFoo (foo: Foo8426) : Foo8425 option =
        match foo with
        | Foo8426.Foo foo -> Some foo
        | Foo8426.Bar -> None
