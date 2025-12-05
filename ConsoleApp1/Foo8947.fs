namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8947 =
    | Foo of Foo8946
    | Bar

[<RequireQualifiedAccess>]
module Foo8947 =
    let foo: Foo8947 = Foo8947.Foo Foo8946.foo

    let tryGetFoo (foo: Foo8947) : Foo8946 option =
        match foo with
        | Foo8947.Foo foo -> Some foo
        | Foo8947.Bar -> None
