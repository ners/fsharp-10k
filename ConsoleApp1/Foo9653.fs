namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9653 = Foo of Foo9652 | Bar

[<RequireQualifiedAccess>]
module Foo9653 =
    let foo: Foo9653 = Foo9653.Foo Foo9652.foo
