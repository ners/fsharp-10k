namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4902 = Foo of Foo4901 | Bar

[<RequireQualifiedAccess>]
module Foo4902 =
    let foo: Foo4902 = Foo4902.Foo Foo4901.foo
