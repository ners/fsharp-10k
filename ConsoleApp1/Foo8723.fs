namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8723 =
    | Foo of Foo8722
    | Bar

[<RequireQualifiedAccess>]
module Foo8723 =
    let foo: Foo8723 = Foo8723.Foo Foo8722.foo

    let tryGetFoo (foo: Foo8723) : Foo8722 option =
        match foo with
        | Foo8723.Foo foo -> Some foo
        | Foo8723.Bar -> None
