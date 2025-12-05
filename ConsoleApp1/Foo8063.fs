namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8063 =
    | Foo of Foo8062
    | Bar

[<RequireQualifiedAccess>]
module Foo8063 =
    let foo: Foo8063 = Foo8063.Foo Foo8062.foo

    let tryGetFoo (foo: Foo8063) : Foo8062 option =
        match foo with
        | Foo8063.Foo foo -> Some foo
        | Foo8063.Bar -> None
