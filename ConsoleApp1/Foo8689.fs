namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8689 =
    | Foo of Foo8688
    | Bar

[<RequireQualifiedAccess>]
module Foo8689 =
    let foo: Foo8689 = Foo8689.Foo Foo8688.foo

    let tryGetFoo (foo: Foo8689) : Foo8688 option =
        match foo with
        | Foo8689.Foo foo -> Some foo
        | Foo8689.Bar -> None
