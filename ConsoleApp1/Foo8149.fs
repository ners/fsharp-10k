namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8149 =
    | Foo of Foo8148
    | Bar

[<RequireQualifiedAccess>]
module Foo8149 =
    let foo: Foo8149 = Foo8149.Foo Foo8148.foo

    let tryGetFoo (foo: Foo8149) : Foo8148 option =
        match foo with
        | Foo8149.Foo foo -> Some foo
        | Foo8149.Bar -> None
