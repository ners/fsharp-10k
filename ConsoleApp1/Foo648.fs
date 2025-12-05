namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo648 =
    | Foo of Foo647
    | Bar

[<RequireQualifiedAccess>]
module Foo648 =
    let foo: Foo648 = Foo648.Foo Foo647.foo

    let tryGetFoo (foo: Foo648) : Foo647 option =
        match foo with
        | Foo648.Foo foo -> Some foo
        | Foo648.Bar -> None
