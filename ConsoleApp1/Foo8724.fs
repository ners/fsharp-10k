namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8724 =
    | Foo of Foo8723
    | Bar

[<RequireQualifiedAccess>]
module Foo8724 =
    let foo: Foo8724 = Foo8724.Foo Foo8723.foo

    let tryGetFoo (foo: Foo8724) : Foo8723 option =
        match foo with
        | Foo8724.Foo foo -> Some foo
        | Foo8724.Bar -> None
