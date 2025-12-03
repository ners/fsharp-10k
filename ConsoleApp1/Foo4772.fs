namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4772 = Foo of Foo4771 | Bar

[<RequireQualifiedAccess>]
module Foo4772 =
    let foo: Foo4772 = Foo4772.Foo Foo4771.foo
