namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4743 = Foo of Foo4742 | Bar

[<RequireQualifiedAccess>]
module Foo4743 =
    let foo: Foo4743 = Foo4743.Foo Foo4742.foo
