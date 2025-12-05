namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8688 =
    | Foo of Foo8687
    | Bar

[<RequireQualifiedAccess>]
module Foo8688 =
    let foo: Foo8688 = Foo8688.Foo Foo8687.foo

    let tryGetFoo (foo: Foo8688) : Foo8687 option =
        match foo with
        | Foo8688.Foo foo -> Some foo
        | Foo8688.Bar -> None
