namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8148 =
    | Foo of Foo8147
    | Bar

[<RequireQualifiedAccess>]
module Foo8148 =
    let foo: Foo8148 = Foo8148.Foo Foo8147.foo

    let tryGetFoo (foo: Foo8148) : Foo8147 option =
        match foo with
        | Foo8148.Foo foo -> Some foo
        | Foo8148.Bar -> None
