namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1129 =
    | Foo of Foo1128
    | Bar

[<RequireQualifiedAccess>]
module Foo1129 =
    let foo: Foo1129 = Foo1129.Foo Foo1128.foo

    let tryGetFoo (foo: Foo1129) : Foo1128 option =
        match foo with
        | Foo1129.Foo foo -> Some foo
        | Foo1129.Bar -> None
