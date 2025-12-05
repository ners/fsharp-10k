namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4210 =
    | Foo of Foo4209
    | Bar

[<RequireQualifiedAccess>]
module Foo4210 =
    let foo: Foo4210 = Foo4210.Foo Foo4209.foo

    let tryGetFoo (foo: Foo4210) : Foo4209 option =
        match foo with
        | Foo4210.Foo foo -> Some foo
        | Foo4210.Bar -> None
