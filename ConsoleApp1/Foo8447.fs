namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8447 =
    | Foo of Foo8446
    | Bar

[<RequireQualifiedAccess>]
module Foo8447 =
    let foo: Foo8447 = Foo8447.Foo Foo8446.foo

    let tryGetFoo (foo: Foo8447) : Foo8446 option =
        match foo with
        | Foo8447.Foo foo -> Some foo
        | Foo8447.Bar -> None
