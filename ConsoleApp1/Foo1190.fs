namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1190 =
    | Foo of Foo1189
    | Bar

[<RequireQualifiedAccess>]
module Foo1190 =
    let foo: Foo1190 = Foo1190.Foo Foo1189.foo

    let tryGetFoo (foo: Foo1190) : Foo1189 option =
        match foo with
        | Foo1190.Foo foo -> Some foo
        | Foo1190.Bar -> None
