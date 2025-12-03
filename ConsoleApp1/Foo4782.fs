namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4782 = Foo of Foo4781 | Bar

[<RequireQualifiedAccess>]
module Foo4782 =
    let foo: Foo4782 = Foo4782.Foo Foo4781.foo
