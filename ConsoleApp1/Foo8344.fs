namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8344 =
    | Foo of Foo8343
    | Bar

[<RequireQualifiedAccess>]
module Foo8344 =
    let foo: Foo8344 = Foo8344.Foo Foo8343.foo

    let tryGetFoo (foo: Foo8344) : Foo8343 option =
        match foo with
        | Foo8344.Foo foo -> Some foo
        | Foo8344.Bar -> None
