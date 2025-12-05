namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1216 =
    | Foo of Foo1215
    | Bar

[<RequireQualifiedAccess>]
module Foo1216 =
    let foo: Foo1216 = Foo1216.Foo Foo1215.foo

    let tryGetFoo (foo: Foo1216) : Foo1215 option =
        match foo with
        | Foo1216.Foo foo -> Some foo
        | Foo1216.Bar -> None
