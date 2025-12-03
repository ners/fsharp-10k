namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5039 = Foo of Foo5038 | Bar

[<RequireQualifiedAccess>]
module Foo5039 =
    let foo: Foo5039 = Foo5039.Foo Foo5038.foo
