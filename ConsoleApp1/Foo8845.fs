namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8845 =
    | Foo of Foo8844
    | Bar

[<RequireQualifiedAccess>]
module Foo8845 =
    let foo: Foo8845 = Foo8845.Foo Foo8844.foo

    let tryGetFoo (foo: Foo8845) : Foo8844 option =
        match foo with
        | Foo8845.Foo foo -> Some foo
        | Foo8845.Bar -> None
