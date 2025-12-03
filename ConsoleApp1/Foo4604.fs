namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4604 = Foo of Foo4603 | Bar

[<RequireQualifiedAccess>]
module Foo4604 =
    let foo: Foo4604 = Foo4604.Foo Foo4603.foo
