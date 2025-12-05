namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1191 =
    | Foo of Foo1190
    | Bar

[<RequireQualifiedAccess>]
module Foo1191 =
    let foo: Foo1191 = Foo1191.Foo Foo1190.foo

    let tryGetFoo (foo: Foo1191) : Foo1190 option =
        match foo with
        | Foo1191.Foo foo -> Some foo
        | Foo1191.Bar -> None
